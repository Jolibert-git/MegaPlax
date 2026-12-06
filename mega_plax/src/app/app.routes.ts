import { Routes } from '@angular/router';
import { AnnotatorPageApp } from './Pages/AnnotatorPage/annotator-page.app';
import { HomePage } from './Pages/HomePage/home-page.app';
import { SupervisorPage } from './Pages/SupervisorPage/supervisor-page.app';
import { DataEntryPage } from './Pages/DataEntryPage/data-entry-page.app';
import { TakeWeight } from './Pages/AnnotatorPage/SubPages/take-weight/take-weight';

export const routes: Routes = [
    {
        path: "",
        component: HomePage
    },

    {
        path: "annotator",
        component: AnnotatorPageApp,
    },

    {
        path: "annotator/weight",
        component: TakeWeight

    },
    
    {
        path: "supervisor",
        component: SupervisorPage
    },

    {
        path: "data",
        component: DataEntryPage
    }
];
