import { TestBed } from '@angular/core/testing';

import { Handover } from './handover';

describe('Handover', () => {
  let service: Handover;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(Handover);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
