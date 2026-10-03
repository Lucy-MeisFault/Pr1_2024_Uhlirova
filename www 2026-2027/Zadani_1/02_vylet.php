<!DOCTYPE html>
<html lang="cs">
<head>
    <meta charset="UTF-8">
    <title>2. Školní výlet</title>
    <style>
        body { font-family: sans-serif; max-width: 500px; margin: 20px auto; }
    </style>
</head>
<body>

<?php

$studentNumber = 20;
$studentTicket = 70;
$teacherNumber = 2;
$teacherTicket = 120;
$busFareProbably = 1000;
$studentCost = $studentNumber * $studentTicket;
$teacherCost = $teacherNumber * $teacherTicket;
$totalCost = $studentCost + $teacherCost + $busFareProbably;
$perStudentCost = $totalCost/$studentNumber;
?>

<h1>Cena školního výletu</h1>

<h2>Zadané údaje</h2>
<ul>
    <li>Počet studentů: <?php echo $studentNumber; ?></li>
    <li>Počet učitelů: <?php echo $teacherNumber; ?></li>
    <li>Doprava za skupinu: <?php echo $busFareProbably; ?> Kč</li>
    <li>Vstupenka student: <?php echo $studentTicket; ?> Kč</li>
    <li>Vstupenka učitel: <?php echo $teacherTicket; ?> Kč</li>
</ul>

<h2>Výpočet</h2>
<p>Vstupenky studentů celkem: <?php echo $studentCost; ?> Kč</p>
<p>Vstupenky učitelů celkem: <?php echo $teacherCost; ?> Kč</p>
<p>Celková cena výletu: <?php echo $totalCost; ?> Kč</p>
<p>Jeden student zaplatí: <?php echo $perStudentCost; ?> Kč</p>

</body>
</html>
