<!DOCTYPE html>
<html lang="cs">
<head>
    <meta charset="UTF-8">
    <title>1. Kalkulačka nákupu</title>
    <style>
        body { font-family: sans-serif; max-width: 500px; margin: 20px auto; }
    </style>
</head>
<body>

<?php

$theCostOfTheThingImBuying = 700;
$theNameOfTheThingImBuying = "Calculator";
$theAmountOfTheThingImBuying = 5;
$deliveryFee = 100;
?>

<h1>Shrnutí objednávky</h1>

<p>Produkt: <?php echo $theNameOfTheThingImBuying; ?></p>
<p>Cena za kus: <?php echo $theCostOfTheThingImBuying; ?> Kč</p>
<p>Počet kusů: <?php echo $theAmountOfTheThingImBuying; ?></p>
<p>Doprava: <?php echo $deliveryFee; ?> Kč</p>

<hr>

<p>Cena zboží bez dopravy: <?php echo $theAmountOfTheThingImBuying * $theCostOfTheThingImBuying; ?> Kč</p>
<p>Celková cena objednávky: <?php echo $theAmountOfTheThingImBuying * $theCostOfTheThingImBuying + $deliveryFee; ?> Kč</p>
<p>Průměrná cena za kus včetně dopravy: <?php echo ($theAmountOfTheThingImBuying * $theCostOfTheThingImBuying + $deliveryFee)/$theAmountOfTheThingImBuying; ?> Kč</p>

</body>
</html>
