import { LayoutDashboard, FolderOpen, Layers3, Disc3, Printer, Calculator, Sparkles, ScanLine, Settings } from 'lucide-react';
export const pages = [
    { path: '/', title: 'Dashboard', icon: LayoutDashboard, description: '' },
    { path: '/projects', title: 'Projects', icon: FolderOpen, description: 'Organize your models, source links and print notes.' },
    { path: '/print-jobs', title: 'Print jobs', icon: Layers3, description: 'Track print duration, material use and outcomes.' },
    { path: '/filaments', title: 'Filaments', icon: Disc3, description: 'Track spool colors, purchase prices and remaining material.' },
    { path: '/printers', title: 'Printers', icon: Printer, description: 'Save printer models, build volumes and power settings.' },
    { path: '/cost-calculator', title: 'Cost calculator', icon: Calculator, description: 'Estimate material, energy and production costs.' },
    { path: '/creator-studio', title: 'Creator Studio', icon: Sparkles, description: 'Prepare photos and review listing drafts before export.' },
    { path: '/print-doctor', title: 'Print Doctor', icon: ScanLine, description: 'Explore possible causes of defects in a print photo.' },
    { path: '/settings', title: 'Settings', icon: Settings, description: '' },
];
