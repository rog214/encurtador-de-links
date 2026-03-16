import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { UrlService } from './services/url.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  urlOriginal = signal('');
  urlCurta = signal('');
  erro = signal('');
  carregando = signal(false);

  constructor(private urlService: UrlService) {}

  aoEncurtar() {
    if (!this.urlOriginal()) return;
    
    this.carregando.set(true);
    this.erro.set('');
    this.urlCurta.set('');

    this.urlService.encurtarUrl(this.urlOriginal()).subscribe({
      next: (res) => {
        this.urlCurta.set(res.urlCurta);
        this.carregando.set(false);
      },
      error: (err) => {
        console.error(err);
        this.erro.set('Falha ao encurtar URL. Tente novamente.');
        this.carregando.set(false);
      }
    });
  }

  copiado = signal(false);

  copiarParaAreaTransferencia() {
    if (navigator.clipboard && navigator.clipboard.writeText) {
      navigator.clipboard.writeText(this.urlCurta())
        .then(() => this.mostrarToast())
        .catch(() => this.fallbackCopiar());
    } else {
      this.fallbackCopiar();
    }
  }

  fallbackCopiar() {
    
    const textArea = document.createElement("textarea");
    textArea.value = this.urlCurta();
    
    
    textArea.style.top = "0";
    textArea.style.left = "0";
    textArea.style.position = "fixed";
    textArea.style.opacity = "0";
    
    document.body.appendChild(textArea);
    textArea.focus();
    textArea.select();

    try {
      const successful = document.execCommand('copy');
      if (successful) {
        this.mostrarToast();
      } else {
        console.error('Falha ao copiar texto via fallback.');
        this.erro.set('Não foi possível copiar. Tente manualmente.');
      }
    } catch (err) {
      console.error('Erro ao executar copy:', err);
      this.erro.set('Erro ao copiar.');
    }

    document.body.removeChild(textArea);
  }

  mostrarToast() {
    this.copiado.set(true);
    setTimeout(() => this.copiado.set(false), 3000);
  }
}
