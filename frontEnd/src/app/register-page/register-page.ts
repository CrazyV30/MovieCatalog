import { HttpClient } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { environment } from '../environment';

@Component({
  imports: [FormsModule],
  selector: 'app-register-page',
  styleUrl: './register-page.css',
  templateUrl: './register-page.html',
})
export class RegisterPage {
  _httpUrl:string = `${environment.apiUrl}/api/User`;
  constructor(
    private http: HttpClient, 
    private router: Router,
    private toastr: ToastrService
  ) {}
  userData = {
    UserName: '',
    Email: '',
    City: '',
    FavoriteGenre: '',
    Password: '',
    ConfirmPassword: ''
  };
  onRegister(form: any) {
    if (form.valid) {
      console.log('Registering user:', form.value);
      this.http.post(this._httpUrl+'/register', form.value ).subscribe(
        (response) => {
          console.log('Registration successful:', response);
          this.toastr.success('Registration successful!', 'Success');
          this.router.navigate(['/login']);
        },
        (error) => {
          console.error('Registration failed:', error);
          this.toastr.error('Registration failed!', 'Error');
        }
      );
    } else {
      console.log('Form is invalid');
    }
  }
  toLogin() {
    this.router.navigate(['/login']);
  }
}
