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
	/// MissionTypeDto, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IMissionTypeDto
	{
		/// <remarks>
		/// name: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// descriptor: 'MissionDescriptorDto' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { name: "", i18nName: "", locName: "", i18nDesc: "", locDesc: "", customAttributes: null } in Contact.<br/>
		/// </remarks>
		IMissionDescriptorDto descriptor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
