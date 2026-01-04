import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
 
  private currentUser: any = null;

  login(user: any) {
    this.currentUser = user;
  }

  logout() {
    this.currentUser = null;
  }

  isLoggedIn(): boolean {
    return this.currentUser !== null;
  }

  getUsername() {
      return this.currentUser ? this.currentUser.username : '';
  }
}
