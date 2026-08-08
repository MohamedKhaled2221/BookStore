import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { BookService } from '../services/book.service';

@Component({
  selector: 'app-book-form',
  templateUrl: './book-form.component.html'
})
export class BookFormComponent implements OnInit {
  form!: FormGroup;
  isEditMode = false;
  bookId: number | null = null;
  submitting = false;
  serverError = '';
  fieldErrors: { [key: string]: string[] } = {};

  constructor(
    private fb: FormBuilder,
    private bookService: BookService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.form = this.fb.group({
      title: ['', [Validators.required, Validators.maxLength(200)]],
      author: ['', [Validators.maxLength(150)]],
      isbn: ['', [Validators.required, Validators.maxLength(20)]],
      category: ['', [Validators.maxLength(100)]],
      availableCopies: [0, [Validators.required, Validators.min(0)]]
    });

    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.isEditMode = true;
      this.bookId = Number(idParam);
      this.loadBook(this.bookId);
    }
  }

  loadBook(id: number): void {
    this.bookService.getBook(id).subscribe({
      next: (book) => {
        this.form.patchValue({
          title: book.title,
          author: book.author,
          isbn: book.isbn,
          category: book.category,
          availableCopies: book.availableCopies
        });
      },
      error: () => {
        this.serverError = 'Could not load this book.';
      }
    });
  }

  // Convenience getter for template access to form controls
  get f() {
    return this.form.controls;
  }

 fieldHasServerError(field: string): boolean {
  const key = this.findServerErrorKey(field);
  return !!key && this.fieldErrors[key]?.length > 0;
}

serverErrorFor(field: string): string {
  const key = this.findServerErrorKey(field);
  return key ? this.fieldErrors[key].join(' ') : '';
}

private findServerErrorKey(field: string): string | undefined {
  return Object.keys(this.fieldErrors).find(
    k => k.toLowerCase() === field.toLowerCase()
  );
}

  onSubmit(): void {
    this.serverError = '';
    this.fieldErrors = {};

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting = true;
    const payload = this.form.value;

    if (this.isEditMode && this.bookId) {
      this.bookService.updateBook(this.bookId, payload).subscribe({
        next: () => this.onSaveSuccess(),
        error: (err: HttpErrorResponse) => this.onSaveError(err)
      });
    } else {
      this.bookService.createBook(payload).subscribe({
        next: () => this.onSaveSuccess(),
        error: (err: HttpErrorResponse) => this.onSaveError(err)
      });
    }
  }

  private onSaveSuccess(): void {
    this.submitting = false;
    this.router.navigate(['/books']);
  }

  private onSaveError(err: HttpErrorResponse): void {
    this.submitting = false;
    this.handleError(err);
  }

  private handleError(err: HttpErrorResponse): void {
    // Matches the ValidationProblemDetails shape returned by the FluentValidation-backed API:
    // { errors: { Title: ["..."], ISBN: ["..."] } }
    if (err.status === 400 && err.error?.errors) {
      this.fieldErrors = err.error.errors;
    } else {
      this.serverError = 'Something went wrong while saving the book. Please try again.';
    }
  }

  cancel(): void {
    this.router.navigate(['/books']);
  }
}
