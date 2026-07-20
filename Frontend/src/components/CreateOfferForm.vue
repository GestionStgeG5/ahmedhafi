<template>
  <div class="form-wrapper">
    <h2>Créer une nouvelle offre de stage</h2>

    <div v-if="successMessage" class="success-banner">
      ✅ {{ successMessage }}
    </div>

    <form @submit.prevent="handleSubmit" novalidate>
      <div class="field">
        <label>Intitulé du poste *</label>
        <input v-model.trim="form.title" type="text" />
        <span v-if="errors.title" class="error">{{ errors.title }}</span>
      </div>

      <div class="field">
        <label>Département / Service *</label>
        <input v-model.trim="form.department" type="text" />
        <span v-if="errors.department" class="error">{{ errors.department }}</span>
      </div>

      <div class="field">
        <label>Description détaillée du stage *</label>
        <textarea v-model.trim="form.description" rows="4"></textarea>
        <span v-if="errors.description" class="error">{{ errors.description }}</span>
      </div>

      <div class="field">
        <label>Technologies requises</label>
        <input v-model.trim="form.technologiesRequired" type="text" placeholder="Ex: C#, Vue.js, SQL" />
      </div>

      <div class="row">
        <div class="field">
          <label>Durée du stage (en mois)</label>
          <input v-model.number="form.durationMonths" type="number" min="1" />
        </div>

        <div class="field">
          <label>Nombre de postes disponibles</label>
          <input v-model.number="form.numberOfPositions" type="number" min="1" />
        </div>
      </div>

      <div class="field">
        <label>Niveau d'étude requis</label>
        <select v-model="form.requiredEducationLevel">
          <option value="">-- Sélectionner --</option>
          <option value="Bac">Bac</option>
          <option value="Bac+2">Bac+2</option>
          <option value="Bac+3">Bac+3</option>
          <option value="Bac+4">Bac+4</option>
          <option value="Bac+5">Bac+5</option>
        </select>
      </div>

      <div class="actions">
        <button type="submit" :disabled="submitting" class="btn-submit">
          {{ submitting ? 'Publication en cours...' : "Publier l'offre" }}
        </button>
      </div>
    </form>
  </div>
</template>

<script>
import offerService from '../services/offerService';

export default {
  name: 'CreateOfferForm',
  emits: ['created'],
  data() {
    return {
      form: this.emptyForm(),
      errors: {},
      submitting: false,
      successMessage: ''
    };
  },
  methods: {
    emptyForm() {
      return {
        title: '',
        department: '',
        description: '',
        technologiesRequired: '',
        durationMonths: null,
        requiredEducationLevel: '',
        numberOfPositions: 1
      };
    },
    validate() {
      this.errors = {};
      if (!this.form.title) this.errors.title = "L'intitulé du poste est obligatoire.";
      if (!this.form.department) this.errors.department = "Le département/service est obligatoire.";
      if (!this.form.description) this.errors.description = "La description détaillée est obligatoire.";
      return Object.keys(this.errors).length === 0;
    },
    async handleSubmit() {
      this.successMessage = '';
      if (!this.validate()) return;

      this.submitting = true;
      try {
        const res = await offerService.createOffer(this.form);
        this.successMessage = "L'offre a été publiée avec succès !";
        this.$emit('created', res.data);
        this.form = this.emptyForm();
      } catch (err) {
        console.error('Erreur lors de la création de l\'offre', err);
        alert("Une erreur est survenue lors de la création de l'offre.");
      } finally {
        this.submitting = false;
      }
    }
  }
};
</script>

<style scoped>
.form-wrapper {
  max-width: 600px;
  margin: 0 auto 40px auto;
  background: white;
  padding: 24px;
  border-radius: 10px;
  border: 1px solid #e5e7eb;
}
.success-banner {
  background: #dcfce7;
  color: #166534;
  padding: 10px 14px;
  border-radius: 6px;
  margin-bottom: 16px;
  font-weight: 600;
}
.field {
  margin-bottom: 16px;
  display: flex;
  flex-direction: column;
}
.row {
  display: flex;
  gap: 16px;
}
.row .field {
  flex: 1;
}
label {
  font-weight: 600;
  margin-bottom: 6px;
  color: #374151;
}
input, textarea, select {
  padding: 8px 10px;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  font-size: 0.95rem;
}
.error {
  color: #b91c1c;
  font-size: 0.8rem;
  margin-top: 4px;
}
.btn-submit {
  background: #2563eb;
  color: white;
  border: none;
  padding: 10px 20px;
  border-radius: 6px;
  cursor: pointer;
  font-weight: 600;
}
.btn-submit:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}
</style>
