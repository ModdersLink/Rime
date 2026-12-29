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
	/// OnlineStatAsset, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IOnlineStatAsset :
		IAsset
	{
		/// <remarks>
		/// StatName: 'CString' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: "" in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		string StatName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatOperation: 'EOnlineStatOperation' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		EOnlineStatOperation StatOperation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
