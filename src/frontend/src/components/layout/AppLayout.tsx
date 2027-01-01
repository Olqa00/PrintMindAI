import { useEffect, useRef, type ReactNode } from 'react'
import { Box, Menu, X, Sun, Moon, Monitor, ChevronRight } from 'lucide-react'
import { NavLink, useLocation } from 'react-router'
import { pages } from '../../app/pages'
import { useTheme } from '../../app/theme'

function Navigation({ close }: { close?: () => void }) {
  return <nav aria-label="Workspace">
    {pages.map(({path, title, icon: Icon}, index) =>
      <div key={path} className={index === 8 ? 'last-link' : undefined}>
        {index === 0 && <div className="label">Workspace</div>}
        {index === 6 && <div className="label">AI tools</div>}
        <NavLink end to={path} onClick={close}>
          <Icon size={19} className={index === 6 || index === 7 ? 'ai' : ''} />{title}
        </NavLink>
      </div>)}
  </nav>
}

function Brand() {
  return <div className="brand"><Box size={29} strokeWidth={2.2} /><span>PrintMind <b>AI</b></span></div>
}

export function AppLayout({ children, status }: { children: ReactNode, status: ReactNode }) {
  const menu = useRef<HTMLDialogElement>(null)
  const { light, toggle } = useTheme()
  const { pathname } = useLocation()
  const title = pages.find(page => page.path === pathname)?.title ?? 'Page not found'
  useEffect(() => {
    document.title = title + ' · PrintMind AI'
    document.getElementById('content')?.focus({ preventScroll: true })
    document.documentElement.scrollTop = 0
  }, [title])
  return <>
    <a className="skip" href="#content">Skip to content</a>
    <aside><Brand /><Navigation /></aside>
    <dialog aria-label="Navigation" ref={menu}>
      <div className="flex items-center justify-between"><Brand />
        <button aria-label="Close menu" onClick={() => menu.current?.close()}><X /></button>
      </div>
      <Navigation close={() => menu.current?.close()} />
    </dialog>
    <div className="workspace">
      <header>
        <button className="mobile" aria-label="Open menu" aria-haspopup="dialog" onClick={() => menu.current?.showModal()}><Menu /></button>
        <span className="crumb"><Monitor size={17} /> Local workspace <ChevronRight size={15} /></span>
        <strong>{title}</strong>
        <div className="ml-auto">{status}</div>
        <button className="theme" onClick={toggle} aria-label={light ? 'Switch to dark mode' : 'Switch to light mode'}>
          {light ? <Moon size={20} /> : <Sun size={20} />}
        </button>
      </header>
      <main id="content" tabIndex={-1}>{children}</main>
    </div>
  </>
}
