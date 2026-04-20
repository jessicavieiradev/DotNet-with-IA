import { useState } from "react";

export default function GenerateRecipePage() {
  const [ingredients, setIngredients] = useState("");
  const [dietaryRestrictions, setDietaryRestrictions] = useState("");
  const [cuisine, setCuisine] = useState("");
  const [recipe, setRecipe] = useState("");

    const askAi = async () => {
    setRecipe("Thinking...");
    const url = `http://localhost:8080/ai/generate-recipe?ingredients=${ingredients}&dietaryRestrictions=${dietaryRestrictions}&cuisine=${cuisine}`;
    try {
      const res = await fetch(url);
      if (!res.ok) {
        throw new Error("Error fetching AI response.");
      }
      const data = await res.text();
      setRecipe(data);
    } catch (error) {
      console.error("Error fetching AI response:", error);
      setRecipe("Something went wrong. Please try again.");
    }
  };

  const inputStyle = `
    w-full bg-white/5 border border-white/10 rounded-xl px-5 py-4 text-white 
    placeholder:text-slate-500 focus:outline-none focus:ring-2 
    focus:ring-white/20 focus:border-white/30 transition-all backdrop-blur-sm
  `;

  return (
    <div className="max-w-3xl mx-auto p-6 flex flex-col gap-8">
      <header>
        <h2 className="text-3xl font-bold text-white mb-2">Generate a recipe</h2>
        <p className="text-slate-400">
          Get a custom recipe with ingredients you have at home!
        </p>
      </header>

      <div className="flex flex-col gap-6">
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div className="md:col-span-2">
            <label className="text-xs font-semibold text-slate-500 uppercase ml-2 mb-2 block">Ingredients</label>
            <input
              type="text"
              value={ingredients}
              onChange={(e) => setIngredients(e.target.value)}
              placeholder="Bread, tomato, spaghetti..."
              className={inputStyle}
            />
          </div>
          
          <div>
            <label className="text-xs font-semibold text-slate-500 uppercase ml-2 mb-2 block">Cuisine</label>
            <input
              type="text"
              value={cuisine}
              onChange={(e) => setCuisine(e.target.value)}
              placeholder="Italian, Mexican..."
              className={inputStyle}
            />
          </div>

          <div>
            <label className="text-xs font-semibold text-slate-500 uppercase ml-2 mb-2 block">Dietary Restrictions</label>
            <input
              type="text"
              value={dietaryRestrictions}
              onChange={(e) => setDietaryRestrictions(e.target.value)}
              placeholder="Gluten-free, vegan..."
              className={inputStyle}
            />
          </div>
        </div>

        <button
          onClick={askAi}
          className="w-full py-4 bg-white text-slate-900 rounded-xl font-bold 
                     hover:bg-slate-200 hover:scale-[1.01] active:scale-95 
                     transition-all shadow-lg cursor-pointer"
        >
          Generate Delicious Recipe ✨
        </button>

        <div className="min-h-50 bg-white/5 border border-white/10 rounded-2xl p-8 
                        backdrop-blur-md shadow-inner relative overflow-hidden">
          <span className="text-[10px] uppercase tracking-widest text-slate-500 font-bold mb-6 block border-b border-white/5 pb-2">
            Chef AI Suggestion
          </span>

          <div className="text-slate-200 leading-relaxed">
            {recipe ? (
              <div className="whitespace-pre-wrap">{recipe}</div>
            ) : (
              <div className="flex flex-col items-center justify-center py-10 text-center">
                <p className="text-slate-500 italic">
                  Fill in the fields above and let the AI cook something up!
                </p>
              </div>
            )}
          </div>

          <div className="absolute -bottom-10 -left-10 w-40 h-40 bg-orange-500/5 blur-3xl rounded-full pointer-events-none" />
        </div>
      </div>
    </div>
  );
}