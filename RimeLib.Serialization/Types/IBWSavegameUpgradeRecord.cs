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
	/// BWSavegameUpgradeRecord, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IBWSavegameUpgradeRecord
	{
		/// <remarks>
		/// UpgradeFunction: 'ExpressionFunctionTypeInfoAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IExpressionFunctionTypeInfoAsset? UpgradeFunction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ToVersion: 'Int32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		int ToVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FromVersion: 'Int32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		int FromVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
