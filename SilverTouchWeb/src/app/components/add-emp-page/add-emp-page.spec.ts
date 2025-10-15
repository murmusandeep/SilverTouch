import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddEmpPage } from './add-emp-page';

describe('AddEmpPage', () => {
  let component: AddEmpPage;
  let fixture: ComponentFixture<AddEmpPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddEmpPage]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddEmpPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
