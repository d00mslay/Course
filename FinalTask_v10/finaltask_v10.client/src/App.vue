<template>
  <h1> NORBIT </h1>

  <div className="selectors">
    <Selector />
  </div>

</template>


<script>
  import Selector from './components/Selector.vue'

  export default {
    components: { Selector }
  }
</script>


<style scoped>
  .selectors {
    display: flex;
    justify-content: space-around;
    width: 80%;
    margin: 0 auto;
  }
</style>
