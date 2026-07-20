<template>
  <div class="app">
    <h1>Publier une offre de stage</h1>
    <CreateOfferForm @created="handleOfferCreated" />
    <OffersList ref="offersList" />
  </div>
</template>

<script>
import OffersList from './components/OffersList.vue';
import CreateOfferForm from './components/CreateOfferForm.vue';

export default {
  name: 'App',
  components: { OffersList, CreateOfferForm },
  methods: {
    handleOfferCreated(offer) {
      this.$refs.offersList.addOffer(offer);
    }
  }
};
</script>

<style>
body {
  font-family: 'Segoe UI', Arial, sans-serif;
  background: #f9fafb;
  margin: 0;
  padding: 40px 20px;
}
h1 {
  text-align: center;
  color: #111827;
  margin-bottom: 30px;
}
</style>
