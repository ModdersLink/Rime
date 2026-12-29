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
	/// SchematicsUpdatePassAsset, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface ISchematicsUpdatePassAsset :
		IAsset
	{
		/// <remarks>
		/// DependsOn: 'SchematicsUpdatePassAsset[]' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IList<ISchematicsUpdatePassAsset?> DependsOn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
