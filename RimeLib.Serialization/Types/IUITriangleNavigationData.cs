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
	/// UITriangleNavigationData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IUITriangleNavigationData
	{
		/// <remarks>
		/// InitialPosition: 'UITrianglePosition' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		UITrianglePosition InitialPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Destinations: 'UITriangleNavigationDestinationData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IUITriangleNavigationDestinationData> Destinations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
