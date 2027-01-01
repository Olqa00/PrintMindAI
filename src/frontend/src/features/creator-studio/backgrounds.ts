export const styles = ['Minimalist', 'Studio', 'Seasonal', 'Lifestyle', 'Custom'] as const
export type Style = typeof styles[number]
export type Background = { style: Style, sourceId: string | null, variant: number, maskWidth: number, maskHeight: number }
export type Selection = { mask: Uint8Array, width: number, height: number }

const colors = {
  Minimalist: [['#f6efe4', '#d2bdab'], ['#d3eee3', '#98bfb8'], ['#dae6fa', '#99adce']],
  Studio: [['#67768e', '#121a27'], ['#59918d', '#122e35'], ['#a88498', '#301f36']],
  Seasonal: [['#fff4db', '#d67748'], ['#f7fafc', '#7ba6bd'], ['#ffdce8', '#9187be']],
  Lifestyle: [['#f3e5cd', '#ab805e'], ['#c5d6c6', '#805d4e'], ['#ebdad1', '#97797c']],
}

export function paintBackground(ctx: CanvasRenderingContext2D, style: Style, variant: number, custom?: HTMLImageElement) {
  const { width: w, height: h } = ctx.canvas
  ctx.fillStyle = '#ffffff'
  ctx.fillRect(0, 0, w, h)
  if (style === 'Custom') {
    if (!custom) return
    const scale = Math.max(w / custom.naturalWidth, h / custom.naturalHeight)
    const width = custom.naturalWidth * scale
    const height = custom.naturalHeight * scale
    ctx.drawImage(custom, (w - width) / 2, (h - height) / 2, width, height)
    return
  }
  const [light, dark] = colors[style][variant]
  const gradient = style === 'Studio' ? ctx.createRadialGradient(w / 2, h * .38, 0, w / 2, h * .38, Math.max(w, h) * .68)
    : ctx.createLinearGradient(0, 0, 0, h)
  gradient.addColorStop(0, light)
  gradient.addColorStop(1, dark)
  ctx.fillStyle = gradient
  ctx.fillRect(0, 0, w, h)
  if (style === 'Lifestyle') {
    ctx.fillStyle = dark
    ctx.fillRect(0, h * .7, w, h * .3)
  }
  if (style === 'Seasonal') {
    ctx.fillStyle = '#ffffff50'
    for (let i = 0; i < 32; i++) {
      ctx.beginPath()
      ctx.arc((i * 37 % 101) * w / 101, (i * 23 % 89) * h / 89, (i % 5 + 1) * Math.min(w, h) / 180, 0, 2 * Math.PI)
      ctx.fill()
    }
  }
}
