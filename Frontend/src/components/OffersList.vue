<template>
  <div class="offers-list">
    <h2>Offres publiées</h2>
    <div v-if="loading">Chargement...</div>
    <div v-else-if="offers.length === 0" class="empty">Aucune offre pour l'instant.</div>

    <div v-for="offer in offers" :key="offer.id" class="offer-card">
      <h3>{{ offer.title }}</h3>
      <p class="dept">{{ offer.department }}</p>
      <span class="badge">{{ offer.status }}</span>
      <p class="desc">{{ offer.description }}</p>
      <ul class="meta">
        <li v-if="offer.technologiesRequired"><strong>Technologies :</strong> {{ offer.technologiesRequired }}</li>
        <li v-if="offer.durationMonths"><strong>Durée :</strong> {{ offer.durationMonths }} mois</li>
        <li v-if="offer.requiredEducationLevel"><strong>Niveau requis :</strong> {{ offer.requiredEducationLevel }}</li>
        <li><strong>Postes disponibles :</strong> {{ offer.numberOfPositions }}</li>
      </ul>
    </div>
  </div>
</template>

<script>
import offerService from '../services/offerService';

export default {
  name: 'OffersList',
  data() {
    return {
      offers: [],
      loading: true
    };
  },
  methods: {
    async fetchOffers() {
      this.loading = true;
      try {
        const res = await offerService.getOffers();
        this.offers = res.data;
      } catch (err) {
        console.error('Erreur lors du chargement des offres', err);
      } finally {
        this.loading = false;
      }
    },
    addOffer(offer) {
      // Insère la nouvelle offre en tête de liste immédiatement, sans recharger
      this.offers.unshift(offer);
    }
  },
  mounted() {
    this.fetchOffers();
  }
};
</script>

<style scoped>
.offers-list {
  max-width: 600px;
  margin: 0 auto;
}
.offer-card {
  background: white;
  border: 1px solid #e5e7eb;
  border-radius: 8px;
  padding: 16px 18px;
  margin-bottom: 12px;
}
.dept {
  color: #6b7280;
  margin: 2px 0 8px 0;
}
.desc {
  margin: 10px 0;
}
.meta {
  list-style: none;
  padding: 0;
  margin: 0;
  font-size: 0.9rem;
  color: #374151;
}
.meta li {
  margin-bottom: 4px;
}
.badge {
  display: inline-block;
  background: #dcfce7;
  color: #166534;
  font-size: 0.75rem;
  font-weight: 600;
  padding: 2px 8px;
  border-radius: 999px;
}
.empty {
  color: #6b7280;
  text-align: center;
  padding: 20px;
}
</style>
