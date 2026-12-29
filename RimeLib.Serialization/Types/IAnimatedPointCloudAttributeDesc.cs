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
	/// AnimatedPointCloudAttributeDesc, declared in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in DAI, Havana, Jupiter, PVZGW1, Warsaw, ValueType in NFS12, Venice.<br/>
	/// </remarks>
	public interface IAnimatedPointCloudAttributeDesc
	{
		/// <remarks>
		/// Usage: 'PointCloudAttributeUsage' in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw, none in NFS12, Venice.<br/>
		/// Default: 0 in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		PointCloudAttributeUsage Usage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IFrameQuantization: 'PointCloudAttributeQuantization' in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw, none in NFS12, Venice.<br/>
		/// Default: 2 in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		PointCloudAttributeQuantization IFrameQuantization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DFrameQuantization: 'PointCloudAttributeQuantization' in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw, none in NFS12, Venice.<br/>
		/// Default: 0 in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		PointCloudAttributeQuantization DFrameQuantization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
