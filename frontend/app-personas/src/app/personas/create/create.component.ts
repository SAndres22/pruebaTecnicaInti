import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { PersonaService } from '../../services/services/persona.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-create',
  templateUrl: './create.component.html',
  styleUrls: ['./create.component.css']
})
export class CreateComponent implements OnInit {
  personaForm!: FormGroup;
  submitting = false;

  constructor(
    private fb: FormBuilder,
    private personaService: PersonaService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.personaForm = this.fb.group({
      nombre: ['', [Validators.required, Validators.minLength(3)]],
      apellido: ['', [Validators.required, Validators.minLength(3)]],
      documentoIdentidad: ['', Validators.required],
      tipoDocumento: ['', Validators.required],
      correo: ['', [Validators.required, Validators.email]],
      telefono: ['', Validators.required]
    });
  }

  get f() {
    return this.personaForm.controls;
  }

  onSubmit(): void {
    if (this.personaForm.invalid) return;

    this.submitting = true;

    this.personaService.create(this.personaForm.value).subscribe({
      next: () => {
        alert('Persona creada con éxito');
        this.router.navigate(['/personas']);
      },
      error: (err) => {
        console.error(err);
        alert('Error al crear la persona');
        this.submitting = false;
      }
    });
  }
}

