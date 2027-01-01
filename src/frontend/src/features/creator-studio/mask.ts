export function pack(mask: Uint8Array) {
  const packed = new Uint8Array(Math.ceil(mask.length / 8))
  mask.forEach((value, i) => { if (value) packed[i >> 3] |= 1 << (i % 8) })
  return packed
}

export function unpack(bytes: Uint8Array, size: number) {
  if (bytes.length !== Math.ceil(size / 8)) throw new Error('Invalid mask.')
  return Uint8Array.from({ length: size }, (_, i) => (bytes[i >> 3] >> (i % 8)) & 1)
}

export function encodeMask(mask: Uint8Array) {
  const bytes = pack(mask)
  let result = ''
  for (let i = 0; i < bytes.length; i += 8192) result += String.fromCharCode(...bytes.subarray(i, i + 8192))
  return btoa(result)
}

export function selectColor(mask: Uint8Array, pixels: Uint8ClampedArray, index: number, tolerance: number) {
  const start = index * 4
  for (let i = 0; i < mask.length; i++) {
    const j = i * 4
    if (Math.abs(pixels[j] - pixels[start]) <= tolerance &&
      Math.abs(pixels[j + 1] - pixels[start + 1]) <= tolerance &&
      Math.abs(pixels[j + 2] - pixels[start + 2]) <= tolerance) mask[i] = 1
  }
}

export function dab(mask: Uint8Array, width: number, x: number, y: number, radius: number, value: number) {
  const height = mask.length / width
  for (let row = Math.max(0, y - radius); row <= Math.min(height - 1, y + radius); row++) {
    const span = Math.floor(Math.sqrt(radius ** 2 - (row - y) ** 2))
    mask.fill(value, row * width + Math.max(0, x - span), row * width + Math.min(width, x + span + 1))
  }
}
