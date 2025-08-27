import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { PersonaService } from '../../services/services/persona.service';
import { Persona } from 'src/app/models/persona';

@Component({
  selector: 'app-details',
  templateUrl: './details.component.html',
  styleUrls: ['./details.component.css']
})
export class DetailsComponent implements OnInit {
  persona: Persona | null = null;
  loading = true;
  error: string | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private personaService: PersonaService
  ) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (id) {
      this.personaService.getById(id).subscribe({
        next: (res) => {
          this.persona = res.data;
          this.loading = false;
        },
        error: () => {
          this.error = 'No se pudo cargar la persona';
          this.loading = false;
        }
      });
    } else {
      this.error = 'ID no válido';
      this.loading = false;
    }
  }

  volver(): void {
    this.router.navigate(['/personas']);
  }

  deletePersona(id: number) {
  if (confirm('¿Seguro que deseas eliminar esta persona?')) {
    this.personaService.delete(id).subscribe(() => {
      this.router.navigate(['/personas']);
    });
  }
}

}
