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
	/// VariableAffectorAsset, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IVariableAffectorAsset :
		IAffectorAsset
	{
		/// <remarks>
		/// Variable: 'AffectorVariable' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 3 in Casablanca, Incom, Kingston, Walrus, 4 in Glacier.<br/>
		/// </remarks>
		AffectorVariable Variable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
