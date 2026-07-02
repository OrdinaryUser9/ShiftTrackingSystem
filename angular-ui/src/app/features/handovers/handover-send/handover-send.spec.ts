import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HandoverSendComponent } from './handover-send';

describe('HandoverSendComponent', () => {
  let component: HandoverSendComponent;
  let fixture: ComponentFixture<HandoverSendComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HandoverSendComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(HandoverSendComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});