import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HandoverList } from './handover-list';

describe('HandoverList', () => {
  let component: HandoverList;
  let fixture: ComponentFixture<HandoverList>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HandoverList],
    }).compileComponents();

    fixture = TestBed.createComponent(HandoverList);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
