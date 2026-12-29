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
	/// RoomManagerEntityData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IRoomManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// RoomGraph: 'RoomGraphRuntimeData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IRoomGraphRuntimeData? RoomGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RestrictsDynamicContentSpawning: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool RestrictsDynamicContentSpawning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
