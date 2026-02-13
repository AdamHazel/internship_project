import { Routes, Route, Navigate } from "react-router-dom";
import HomeScreen from "../home/Home";
import GameScreen from "../games/Games";
import CompaniesScreen from "../companies/Companies";
import PricePlansScreen from "../price_plans/PricePlans";
import OppsieScreen from "../oops/oops";

import paths from "@/constants/route_paths";

export default function MainContent() {
  return (
    <Routes>
      <Route path={paths.home} element={<HomeScreen />} />
      <Route path={paths.games} element={<GameScreen />} />
      <Route path={paths.companies} element={<CompaniesScreen />} />
      <Route path={paths.pricePlans} element={<PricePlansScreen />} />
      <Route path={paths.oopsie} element={<OppsieScreen />} />
      <Route
        path={paths.default}
        element={<Navigate to={paths.oopsie} replace />}
      />
    </Routes>
  );
}
