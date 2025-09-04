import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api';

@Component({
  selector: 'app-nueva-orden',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './nueva-orden.html',
  styleUrls: ['./nueva-orden.scss']
})
export class NuevaOrdenComponent implements OnInit {
  persons:any[] = [];
  items:any[] = [];
  selectedPersonId:number|null = null;
  details:{ itemId:number; quantity:number }[] = [];

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.api.getPersons().subscribe(r => this.persons = r);
    this.api.getItems().subscribe(r => this.items = r);
  }

  addDetail(itemId:number, qty:number){
    if (!itemId || qty<=0) return;
    this.details.push({ itemId, quantity: qty });
  }

  removeDetail(i:number){ this.details.splice(i,1); }

  getItem(id:number){ return this.items.find(x => x.id === id); }
  lineTotal(d:{itemId:number; quantity:number}){ return (this.getItem(d.itemId)?.price ?? 0) * d.quantity; }
  get total(){ return this.details.reduce((s,d)=> s + this.lineTotal(d), 0); }

  save(){
    if(!this.selectedPersonId || this.details.length===0){ alert('Completa persona y detalles'); return; }
    const payload = { personId: this.selectedPersonId, details: this.details };
    this.api.createOrder(payload).subscribe({
      next: () => { alert('Orden creada ✅'); this.details = []; },
      error: err => alert('Error: ' + (err?.error || 'ver consola'))
    });
  }
}
