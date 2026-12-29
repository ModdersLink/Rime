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
	/// ForceCardEventInfo, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Whiteshark.<br/>
	/// </remarks>
	public interface IForceCardEventInfo
	{
		/// <remarks>
		/// Card: 'Guid' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Whiteshark.<br/>
		/// </remarks>
		Guid Card
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventIds: 'Int32[]' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IList<int> EventIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
