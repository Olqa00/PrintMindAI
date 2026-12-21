import { useState } from 'react'
import { Button } from '../../components/ui'

export function Presets<T extends object>({ group, value, apply }: {
  group: string, value: T, apply: (next: T) => void
}) {
  const key = 'printmind.' + group + '.v1'
  const [name, setName] = useState('')
  const [error, setError] = useState(false)
  const [presets, setPresets] = useState<{ name: string, value: T }[]>(() => {
    try {
      const entries = JSON.parse(localStorage.getItem(key) ?? '[]')
      return Array.isArray(entries) ? entries.filter(e => typeof e?.name === 'string' && e.value &&
        Object.keys(value).every(k => Object.hasOwn(e.value, k))) : []
    } catch { return [] }
  })
  function persist(next: typeof presets) {
    try {
      localStorage.setItem(key, JSON.stringify(next))
      setPresets(next)
      setName('')
      setError(false)
    } catch { setError(true) }
  }
  return <details>
    <summary>{group} presets · this browser</summary>
    <div className="job-fields mt-3">
      <label>New preset name<input value={name} maxLength={50} onChange={e => setName(e.target.value)} /></label>
      <Button disabled={!name.trim() || presets.some(p => p.name === name.trim())}
        onClick={() => persist([...presets, { name: name.trim(), value }])}>Save preset</Button>
      {presets.map(p => <div key={p.name} className="flex flex-wrap gap-2">
        <Button onClick={() => apply(p.value)}>Apply {p.name}</Button>
        <Button aria-label={'Remove ' + p.name} onClick={() => persist(presets.filter(item => item !== p))}>Remove</Button>
      </div>)}
      {error && <p role="alert">Browser storage unavailable.</p>}
    </div>
  </details>
}
