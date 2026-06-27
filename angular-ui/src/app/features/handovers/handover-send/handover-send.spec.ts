import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HandoverSend } from './handover-send';

describe('HandoverSend', () => {
  let component: HandoverSend;
  let fixture: ComponentFixture<HandoverSend>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HandoverSend],
    }).compileComponents();

    fixture = TestBed.createComponent(HandoverSend);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
