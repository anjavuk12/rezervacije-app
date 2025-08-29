import React, { useEffect, useState } from "react";
import axios from "axios";

export default function Rezervacije() {
  const [rezervacije, setRezervacije] = useState([]);
  const [ime, setIme] = useState("");
  const [datum, setDatum] = useState("");
  const [termin, setTermin] = useState("");

  useEffect(() => {
    fetchRezervacije();
  }, []);

  const fetchRezervacije = async () => {
    const res = await axios.get("https://localhost:7045/api/rezervacije");
    setRezervacije(res.data);
  };

  const addRezervacija = async () => {
    await axios.post("https://localhost:7045/api/rezervacije", {
      ime,
      datum,
      termin
    });
    fetchRezervacije();
  };

  const deleteRezervacija = async (id) => {
    await axios.delete(`https://localhost:7045/api/rezervacije/${id}`);
    fetchRezervacije();
  };

  return (
    <div>
      <h2>Rezervacija termina</h2>
      <input placeholder="Ime" value={ime} onChange={(e) => setIme(e.target.value)} />
      <input type="date" value={datum} onChange={(e) => setDatum(e.target.value)} />
      <input placeholder="Termin" value={termin} onChange={(e) => setTermin(e.target.value)} />
      <button onClick={addRezervacija}>Dodaj</button>

      <ul>
        {rezervacije.map((r) => (
          <li key={r.id}>
            {r.ime} - {r.datum} - {r.termin}
            <button onClick={() => deleteRezervacija(r.id)}>Obriši</button>
          </li>
        ))}
      </ul>
    </div>
  );
}