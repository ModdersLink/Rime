///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// PedestrianSpawnProperty, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IPedestrianSpawnProperty
	{
		/// <summary>
		/// The type of PedestrianSpawnProperty.DefaultRecipe, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x11c794d7?: '_type_0x11c794d7' from Dingo.<br/>
		/// I_type_0x1de5a5ae?: '_type_0x1de5a5ae' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union DefaultRecipeUnion(I_type_0x11c794d7?, I_type_0x1de5a5ae?);

		/// <remarks>
		/// DefaultRecipe: '_type_0x11c794d7' in Dingo, '_type_0x1de5a5ae' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		DefaultRecipeUnion DefaultRecipe
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Probability: 'Int32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 100 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		int Probability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
