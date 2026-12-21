import type { Adjustment, Crop, Recipe } from './mediaApi'

export const neutral: Adjustment = { brightness: 0, contrast: 0, saturation: 0, temperature: 0 }

export function initial(width: number, height: number): Recipe {
  return { adjustment: neutral, crop: { x: 0, y: 0, width, height }, flipX: false, flipY: false, rotation: 0, width, height }
}

export function centered(width: number, height: number, ratio: number): Crop {
  const w = Math.max(1, Math.min(width, Math.round(height * ratio)))
  const h = Math.max(1, Math.min(height, Math.round(width / ratio)))
  return { x: Math.floor((width - w) / 2), y: Math.floor((height - h) / 2), width: w, height: h }
}

export function adjust(pixels: Uint8ClampedArray, values: Adjustment) {
  const contrast = 1 + values.contrast / 100
  const saturation = 1 + values.saturation / 100
  const warmth = values.temperature * 255 / 500
  const offset = values.brightness * 2.55 + 127.5 * (1 - contrast)
  for (let i = 0; i < pixels.length; i += 4) {
    const gray = pixels[i] * .2126 + pixels[i + 1] * .7152 + pixels[i + 2] * .0722
    for (let channel = 0; channel < 3; channel++) {
      const value = gray + (pixels[i + channel] - gray) * saturation
      pixels[i + channel] = value * contrast + offset + (1 - channel) * warmth
    }
  }
}

export function draw(canvas: HTMLCanvasElement, image: HTMLImageElement, recipe: Recipe) {
  const { crop, height, rotation, width } = recipe
  const ratio = Math.min(1, 1200 / Math.max(width, height))
  canvas.width = Math.max(1, Math.round(width * ratio))
  canvas.height = Math.max(1, Math.round(height * ratio))
  const context = canvas.getContext('2d', { willReadFrequently: true })
  if (!context) throw new Error('Canvas unavailable')
  const turn = rotation % 180 !== 0
  context.translate(canvas.width / 2, canvas.height / 2)
  context.scale(canvas.width / (turn ? crop.height : crop.width), canvas.height / (turn ? crop.width : crop.height))
  context.rotate(rotation * Math.PI / 180)
  context.scale(recipe.flipX ? -1 : 1, recipe.flipY ? -1 : 1)
  context.drawImage(image, -crop.x - crop.width / 2, -crop.y - crop.height / 2)
  const frame = context.getImageData(0, 0, canvas.width, canvas.height)
  adjust(frame.data, recipe.adjustment)
  context.putImageData(frame, 0, 0)
}
