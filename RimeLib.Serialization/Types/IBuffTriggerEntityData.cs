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
	/// BuffTriggerEntityData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IBuffTriggerEntityData :
		IGeometryTriggerEntityData
	{
		/// <remarks>
		/// ModifierStatList: 'BWStatsList' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWStatsList? ModifierStatList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamId: 'TeamId' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		new TeamId TeamId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
