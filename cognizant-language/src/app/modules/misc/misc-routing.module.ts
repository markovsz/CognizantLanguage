import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { HealthReportComponent } from './components/health-report/health-report.component';

const routes: Routes = [
  {path: "/health", component: HealthReportComponent}
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class MiscRoutingModule { }
