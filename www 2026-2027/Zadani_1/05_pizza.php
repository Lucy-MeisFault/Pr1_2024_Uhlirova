<!DOCTYPE html>
<html lang="cs">
<head>
    <meta charset="UTF-8">
    <title>5. Objednávka pizzy</title>
    <style>
        body { font-family: sans-serif; max-width: 400px; margin: 20px auto; }
        .uctenka { border: 1px dashed black; padding: 15px; }
        .celkem { font-weight: bold; background: yellow; padding: 5px; }
    </style>
</head>
<body>

<?php
$pizzaName = "Canadian";
$pizzaCount = 5;
$pricePerPizza = 200;
$drinkCount = 5;
$pricePerDrink = 50;
$deliveryFee = 80;
$numberOfPeople = 6;

$totalPizzaPrice = $pizzaCount * $pricePerPizza;
$totalDrinkPrice = $drinkCount * $pricePerDrink;
$totalPrice = $totalDrinkPrice + $totalPizzaPrice + $deliveryFee;
$pricePerPerson = $totalPrice / $numberOfPeople;
?>

<div class="uctenka">
    <h1>Účtenka</h1>

    <ul>
        <li><?php echo $pizzaName; ?> x <?php echo $pizzaCount; ?> = <?php echo $totalPizzaPrice; ?> Kč</li>
        <li>Nápoje x <?php echo $drinkCount; ?> = <?php echo $totalDrinkPrice; ?> Kč</li>
        <li>Doprava = <?php echo $deliveryFee; ?> Kč</li>
    </ul>

    <p class="celkem">Celkem: <?php echo $totalPrice; ?> Kč</p>

    <p>Počet lidí: <?php echo $numberOfPeople; ?></p>
    <p>Na jednoho člověka: <?php echo round($pricePerPerson, 2); ?> Kč</p>
</div>

</body>
</html>
