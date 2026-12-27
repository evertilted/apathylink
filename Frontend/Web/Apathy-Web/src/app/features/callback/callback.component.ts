import { Component, inject, OnInit } from "@angular/core";
import { AuthService } from "../../core/auth/auth.service";
import { Router } from "@angular/router";

@Component({
  selector: 'app-callback',
  standalone: true,
  template: `<p>Signing in...</p>`
})
export class CallbackComponent implements OnInit {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  ngOnInit(): void {
    this.router.navigate(['/']);
  }
}
