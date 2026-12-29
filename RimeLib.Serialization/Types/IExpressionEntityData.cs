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
	/// ExpressionEntityData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IExpressionEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphAsset: 'ExpressionNodeGraphAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IExpressionNodeGraphAsset? GraphAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
