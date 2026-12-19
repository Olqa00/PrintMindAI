import { createRoot } from 'react-dom/client'
import { App } from './App'
import { initializeTheme } from './app/theme'
import './styles/globals.css'
import './style.css'

initializeTheme()
createRoot(document.getElementById('root')!).render(<App />)
