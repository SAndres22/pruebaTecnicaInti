import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { PersonaService } from '../../services/services/persona.service';

@Component({
  selector: 'app-edit',
  templateUrl: './edit.component.html',
  styleUrls: ['./edit.component.css']
})
export class EditComponent implements OnInit {
  personaForm!: FormGroup;
  submitting = false;
  personaId!: number;

  constructor(
    private fb: FormBuilder,
    private personaService: PersonaService,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    // Obtenemos el id de la ruta
    this.personaId = Number(this.route.snapshot.paramMap.get('id'));

    // Inicializamos el formulario
    this.personaForm = this.fb.group({
      nombre: ['', [Validators.required, Validators.minLength(3)]],
      apellido: ['', [Validators.required, Validators.minLength(3)]],
      documentoIdentidad: ['', Validators.required],
      tipoDocumento: ['', Validators.required],
      correo: ['', [Validators.required, Validators.email]],
      telefono: ['', Validators.required]
    });

    // Cargar datos existentes
    this.personaService.getById(this.personaId).subscribe({
      next: (res) => {
        this.personaForm.patchValue(res.data); // llena el formulario
      },
      error: (err) => {
        console.error(err);
        alert('Error al cargar la persona');
        this.router.navigate(['/personas']);
      }
    });
  }

  get f() {
    return this.personaForm.controls;
  }

  onSubmit(): void {
  if (this.personaForm.invalid) return;

  this.submitting = true;

  // Creamos un objeto para enviar a la API con id incluido
  const payload = { id: this.personaId, ...this.personaForm.value };

  this.personaService.update(this.personaId, payload).subscribe({
    next: () => {
      alert('Persona actualizada con éxito');
      this.router.navigate(['/personas']);
    },
    error: (err) => {
      console.error(err);
      alert('Error al actualizar la persona');
      this.submitting = false;
    }
  });
}

}

