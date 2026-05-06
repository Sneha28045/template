<style>
    body {
      margin: 0;
      font-family: Arial;
    }

    .container {
      display: flex;
      background-color: lightgrey;
    }

    /* LEFT SIDEBAR */
    .left {
      width: 250px;
      height: 100vh;
      background:white;
      padding: 20px;
      box-sizing: border-box;
      padding-left:20px;
    }

    .left img {
      width: 100px;
      height: 100px;
      border-radius: 10px;
    }

    .text {
      display: block;
      margin-top: 10px;
    }

    .text-1 {
      font-weight: bold;
      font-size: 20px;
    }

    .text-3 {
      color: green;
    }

    .icons {
      margin-top: 20px;
    }

    .icons span {
      display: flex;
      align-items: center;
      gap: 10px;
      padding: 8px;
      cursor: pointer;
    }

    .icons span:hover {
      background: lightgreen;
    }

    .symbol {
      margin-right: 10px;
      cursor: pointer;
      padding-top:20px;
    }

    /* RIGHT SIDE */
    .middle {
      flex: 1;
      padding: 20px;
    }

    .name {
      font-size: 24px;
      font-weight: bold;
    }

    /* FILTER BUTTONS */
    .item {
      display: flex;
      gap: 10px;
      align-items: center;
      margin: 20px 0;
      
    }

    .item button {
      padding: 6px 12px;
      border: 1px solid #ccc;
      background: white;
      cursor: pointer;
    }
   .photos {
  display: grid;
  /* Creates exactly 3 columns of equal size side-by-side */
  grid-template-columns: repeat(3, 1fr); 
  gap: 20px; /* Uniform horizontal and vertical spacing */
}
.photo img{
    width: 100%;
  height: 600px;      /* fixed height */
  object-fit: cover;  /* KEY LINE */
}

/* Optional card styling to give it that crisp white card look */
.photo {
  background: white;
  padding: 0;
  
  
}

.photo p {
  padding: 0 12px; /* Adds space inside the card text areas */
}
