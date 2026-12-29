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
	/// RarityGenerationEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IRarityGenerationEntityData :
		IEntityData
	{
		/// <remarks>
		/// RarityTable: 'RarityGenerationTable' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Rows: null } in Morrison.<br/>
		/// </remarks>
		IRarityGenerationTable RarityTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GenerateRarityOnPropertyChange: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool GenerateRarityOnPropertyChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
