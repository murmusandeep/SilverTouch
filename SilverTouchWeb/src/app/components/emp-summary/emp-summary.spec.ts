import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EmpSummary } from './emp-summary';

describe('EmpSummary', () => {
  let component: EmpSummary;
  let fixture: ComponentFixture<EmpSummary>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EmpSummary]
    })
    .compileComponents();

    fixture = TestBed.createComponent(EmpSummary);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
