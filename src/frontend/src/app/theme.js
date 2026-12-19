import { useState } from 'react';
const key = 'printmind.theme';
function apply(theme) {
    document.documentElement.dataset.theme = theme;
}
export function initializeTheme() {
    let theme = 'dark';
    try {
        if (localStorage.getItem(key) === 'light')
            theme = 'light';
    }
    catch { /* Storage is optional. */ }
    apply(theme);
}
export function useTheme() {
    const [light, setLight] = useState(document.documentElement.dataset.theme === 'light');
    function toggle() {
        const next = light ? 'dark' : 'light';
        apply(next);
        setLight(!light);
        try {
            localStorage.setItem(key, next);
        }
        catch { /* Keep this session usable. */ }
    }
    return { light, toggle };
}
