<!DOCTYPE html>
<html lang="cs">
<head>
    <meta charset="UTF-8">
    <title>4. Spotřeba automobilu</title>
    <style>
        body { font-family: sans-serif; max-width: 500px; margin: 20px auto; }
        table { border-collapse: collapse; }
        th, td { border: 1px solid black; padding: 6px 12px; text-align: left; }
    </style>
</head>
<body>

<?php

$km = 165;
$litersUsed = 30;
$pricePerLiter = 45;
$consumption = round((($litersUsed/$km) * 100), 2);
$fuelPrice = round($pricePerLiter*$litersUsed, 2);
$pricePerKm = round(($litersUsed*$pricePerLiter) / $km, 2);
?>

<h1>Kalkulačka spotřeby</h1>

<table>
    <tr>
        <th>Údaj</th>
        <th>Hodnota</th>
    </tr>
    <tr>
        <td>Ujeté kilometry</td>
        <td><?php echo $km; ?> km</td>
    </tr>
    <tr>
        <td>Spotřebované palivo</td>
        <td><?php echo $litersUsed; ?> l</td>
    </tr>
    <tr>
        <td>Cena za litr</td>
        <td><?php echo $pricePerLiter; ?> Kč</td>
    </tr>
    <tr>
        <td>Průměrná spotřeba na 100 km</td>
        <td><?php echo $consumption; ?> l</td>
    </tr>
    <tr>
        <td>Celková cena paliva</td>
        <td><?php echo $fuelPrice; ?> Kč</td>
    </tr>
    <tr>
        <td>Cena za 1 km</td>
        <td><?php echo $pricePerKm; ?> Kč</td>
    </tr>
</table>

</body>
</html>
