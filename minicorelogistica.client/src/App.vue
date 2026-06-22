<template>
  <main class="page">
    <header class="hero">
      <span class="tag">.NET + Vue.js</span>
      <h1>Mini Core de Logística</h1>
      <p>
        Calcula el costo total de envíos por repartidor dentro de un rango de fechas,
        aplicando la tarifa por kilogramo según la zona de entrega.
      </p>
    </header>

    <section class="card">
      <h2>Filtro por rango de fechas</h2>

      <form class="filter-form" @submit.prevent="calcularCostos">
        <label>
          Fecha Inicio
          <input v-model="filtro.fechaInicio" type="date" />
        </label>

        <label>
          Fecha Fin
          <input v-model="filtro.fechaFin" type="date" />
        </label>

        <button type="submit">Calcular costos</button>
      </form>

      <p v-if="mensaje" class="message">{{ mensaje }}</p>
    </section>

    <section class="summary-grid">
      <article>
        <strong>{{ totalEnvios }}</strong>
        <span>Envíos filtrados</span>
      </article>

      <article>
        <strong>{{ totalKg.toFixed(2) }} kg</strong>
        <span>Total de kilogramos</span>
      </article>

      <article>
        <strong>$ {{ costoGeneral.toFixed(2) }}</strong>
        <span>Costo total general</span>
      </article>
    </section>

    <section class="card">
      <h2>Resultado por repartidor</h2>

      <section class="table-wrap">
        <table>
          <thead>
            <tr>
              <th>Repartidor</th>
              <th>Envíos</th>
              <th>Total kg</th>
              <th>Zona(s)</th>
              <th>Tarifa aplicada</th>
              <th>Costo total</th>
            </tr>
          </thead>

          <tbody>
            <tr v-for="item in resultados" :key="item.repartidor">
              <td>{{ item.repartidor }}</td>
              <td>{{ item.cantidadEnvios }}</td>
              <td>{{ item.cantidadEnvios === 0 ? '—' : item.totalKg.toFixed(2) + ' kg' }}</td>
              <td>{{ item.zonas }}</td>
              <td>{{ item.tarifasAplicadas }}</td>
              <td>{{ item.cantidadEnvios === 0 ? 'No aplica' : '$ ' + item.costoTotal.toFixed(2) }}</td>
            </tr>
          </tbody>
        </table>
      </section>
    </section>

    <section class="card explanation">
      <h2>Cómo funciona el Mini Core</h2>
      <p>
        El frontend envía el rango de fechas al backend. El controller recibe las fechas,
        llama al servicio de logística, filtra los envíos por repartidor y calcula cada costo
        multiplicando el peso del envío por la tarifa de la zona.
      </p>

      <code>Costo total = suma de (peso_kg × tarifa_por_kg)</code>
    </section>
  </main>
</template>

<script>
import axios from 'axios'

export default {
  data() {
    return {
      apiUrl: import.meta.env.VITE_API_URL,
      filtro: {
        fechaInicio: '2025-05-01',
        fechaFin: '2025-05-31'
      },
      resultados: [],
      mensaje: ''
    }
  },

  computed: {
    totalEnvios() {
      return this.resultados.reduce((total, item) => total + item.cantidadEnvios, 0)
    },

    totalKg() {
      return this.resultados.reduce((total, item) => total + item.totalKg, 0)
    },

    costoGeneral() {
      return this.resultados.reduce((total, item) => total + item.costoTotal, 0)
    }
  },

  methods: {
    async calcularCostos() {
      try {
        this.mensaje = ''

        const respuesta = await axios.post(`${this.apiUrl}/api/Logistica/calcular`, this.filtro)

        this.resultados = respuesta.data
      } catch (error) {
        this.mensaje = error.response?.data?.mensaje || 'No se pudo calcular la información.'
      }
    }
  },

  mounted() {
    this.calcularCostos()
  }
}
</script>
