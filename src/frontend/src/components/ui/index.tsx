import { useId, type ComponentProps } from 'react'

export function Button(props: ComponentProps<'button'>) {
  return <button type="button" data-slot="button" {...props} />
}

export function Card(props: ComponentProps<'section'>) {
  return <section {...props} data-slot="card" className={'card ' + (props.className ?? '')} />
}

export function Badge({ children }: ComponentProps<'span'>) {
  return <span data-slot="badge" className="badge">{children}</span>
}

export function Input({ label, ...props }: ComponentProps<'input'> & { label: string }) {
  const id = useId()
  return <label className="grid gap-2" htmlFor={props.id ?? id}>{label}
    <input {...props} id={props.id ?? id} data-slot="input" />
  </label>
}
