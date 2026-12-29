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
	/// CharStorageDataDto, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ICharStorageDataDto :
		IDataContainer
	{
		/// <remarks>
		/// Data: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// metadata: 'JsonMap' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IJsonMap? metadata
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
