import { expect, it } from 'vitest'
import { dab, encodeMask, pack, selectColor, unpack } from './mask'

it('packs across byte boundaries without filling padding', () => {
  // Arrange
  const mask = Uint8Array.of(1, 0, 1, 0, 1, 0, 1, 0, 1)

  // Act
  const bytes = pack(mask)

  // Assert
  expect([...bytes]).toEqual([85, 1])
  expect(unpack(bytes, 9)).toEqual(mask)
  expect(encodeMask(mask)).toBe('VQE=')
  expect(() => unpack(bytes, 8)).toThrow()
})

it('clips brush strokes at the edge and supports erasing', () => {
  // Arrange
  const mask = new Uint8Array(9)

  // Act
  dab(mask, 3, 0, 0, 1, 1)
  dab(mask, 3, 2, 0, 1, 0)

  // Assert
  expect([...mask]).toEqual([1, 0, 0, 1, 0, 0, 0, 0, 0])
})

it('matches only colors within tolerance and keeps previous selections', () => {
  // Arrange
  const pixels = Uint8ClampedArray.of(5, 6, 7, 255, 7, 6, 7, 255, 8, 6, 7, 255, 50, 50, 50, 255)
  const mask = Uint8Array.of(0, 0, 0, 1)

  // Act
  selectColor(mask, pixels, 0, 2)

  // Assert
  expect([...mask]).toEqual([1, 1, 0, 1])
})
