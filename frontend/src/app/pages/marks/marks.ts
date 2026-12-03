import { Component, inject } from '@angular/core';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-marks',
  imports: [],
  templateUrl: './marks.html',
  styleUrl: './marks.css'
})
export class Marks {
  auth = inject(AuthService);
}