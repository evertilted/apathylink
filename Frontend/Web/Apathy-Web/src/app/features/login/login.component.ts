import { Component, inject, OnInit } from "@angular/core";
import { AuthService } from "../../core/auth/auth.service";

@Component({
  selector: 'app-login',
  standalone: true,
  template: `<p>Redirecting to Keycloak...</p>`
})
export class LogInComponent implements OnInit{
  private readonly authService = inject(AuthService);

  ngOnInit(): void {
    this.authService.logIn();
  }
}
