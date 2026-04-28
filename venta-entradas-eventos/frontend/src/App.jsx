import { useEffect, useState } from 'react';
import axios from 'axios';

const api = axios.create({ baseURL: import.meta.env.VITE_API_URL ?? 'http://localhost:5000' });

export default function App() {
  const [events, setEvents] = useState([]);
  const [query, setQuery] = useState('');

  useEffect(() => { api.get('/events').then(r => setEvents(r.data)); }, []);

  const filtered = events.filter(e => e.name?.toLowerCase().includes(query.toLowerCase()));

  return (
    <main style={{ maxWidth: 900, margin: '0 auto', fontFamily: 'Arial' }}>
      <h1>Venta de Entradas a Eventos</h1>
      <input placeholder="Buscar evento" value={query} onChange={e => setQuery(e.target.value)} />
      <ul>
        {filtered.map(e => <li key={e.id}><strong>{e.name}</strong> - {new Date(e.date).toLocaleString()}</li>)}
      </ul>
    </main>
  );
}
