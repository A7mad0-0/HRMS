import { Component, signal } from '@angular/core';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router'; // these three 3️⃣
@Component({
  // component , directives , module , pipe
  imports: [RouterOutlet, RouterLink, RouterLinkActive], // 👈🏻
  selector: 'app-root',
  styleUrl: './app.component.css',
  templateUrl: './app.component.html',
})
export class App {}
