import { Component, inject } from "@angular/core";
import { AuthService } from "../../core/auth/auth.service";

@Component({
  selector: 'app-home',
  standalone: true,
  template: `<h1>Hello, {{ authService.authState().isLoggedIn ? authService.userClaims().login : 'guest' }}</h1><button (click)="logOut()">log out</button>`
})
export class HomeComponent {
  readonly authService = inject(AuthService);

  public logOut() {
    this.authService.logOut();
  }
}
