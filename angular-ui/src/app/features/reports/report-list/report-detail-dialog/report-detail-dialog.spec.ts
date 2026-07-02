import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ReportDetailDialog } from './report-detail-dialog';

describe('ReportDetailDialog', () => {
  let component: ReportDetailDialog;
  let fixture: ComponentFixture<ReportDetailDialog>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ReportDetailDialog],
    }).compileComponents();

    fixture = TestBed.createComponent(ReportDetailDialog);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
