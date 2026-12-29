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
	/// VoObjectPropertiesReader, declared in Incom, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Incom, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IVoObjectPropertiesReader
	{
		/// <remarks>
		/// ObjectName: 'CString' in Incom, Tunguska, Walrus.<br/>
		/// Flags: LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: "VO Audio Name" in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		string ObjectName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectType: 'VoiceOverObjectType' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: 1 in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		VoiceOverObjectType ObjectType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
