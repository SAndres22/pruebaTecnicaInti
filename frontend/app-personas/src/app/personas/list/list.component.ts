import { Component, OnInit } from '@angular/core';
import { PersonaService} from '../../services/services/persona.service';
import { Persona } from '../../models/persona';

@Component({
  selector: 'app-list',
  templateUrl: './list.component.html',
  styleUrls: ['./list.component.css']
})
export class ListComponent implements OnInit {
  personas: Persona[] = [];

  constructor(private personaService: PersonaService) {}

  ngOnInit(): void {
    this.personaService.getAll().subscribe({
      next: (res) => {
        this.personas = res.data;
        console.log('Personas cargadas:', this.personas);
      },
      error: (err) => console.error('Error cargando personas', err)
    });
  }

  deletePersona(id: number) {
    if (confirm('¿Seguro que deseas eliminar esta persona?')) {
      this.personaService.delete(id).subscribe(() => {
        this.personas = this.personas.filter(p => p.id !== id);
      });
    }
  }
}
