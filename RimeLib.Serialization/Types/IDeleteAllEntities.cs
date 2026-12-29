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
	/// DeleteAllEntities, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IDeleteAllEntities :
		IOperation
	{
		/// <remarks>
		/// LevelStructure: 'PGSLevelStructureDescription' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IPGSLevelStructureDescription? LevelStructure
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllLayers: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool AllLayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
